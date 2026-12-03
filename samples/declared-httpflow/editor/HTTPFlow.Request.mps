<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="f881564c-3891-4df1-b144-fee7b01379e7" name="HTTPFlow.Request">
  <nodes>
    <node id="452f9afc-805e-4133-9a75-ab22f39e850b" concept="Editor.Notation" name="HTTPFlow.Request">
      <properties>
        <conceptKey>HTTPFlow.Request</conceptKey>
        <variant>default</variant>
      </properties>
      <children role="root">
            <node id="a0bef44a-2da5-4567-b6d7-29dc21251ba1" concept="Editor.Sequence">
              <children role="cells">
                        <node id="c415897e-88ce-40e9-b8d2-0fadb36013f1" concept="Editor.Line">
                          <children role="cells">
                                        <node id="0eceef44-bbb1-42eb-984e-d0b974abb3b5" concept="Editor.Keyword" name="Request:">
                                          <properties>
                                            <text>Request:</text>
                                          </properties>
                                        </node>
                                        <node id="ee3e61da-302c-4806-8c30-029acc7e4c67" concept="Editor.Space" />
                                        <node id="82a9101a-97c4-4b56-bd09-9f0a7f2b6c7e" concept="Editor.Property" name="name">
                                          <properties>
                                            <slot>name</slot>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="1301e10d-d19f-4764-b10e-7b72c202df53" concept="Editor.Line">
                          <children role="cells">
                                        <node id="f5215169-8df1-4f8f-a682-2472351fc9ed" concept="Editor.Property" name="method">
                                          <properties>
                                            <slot>method</slot>
                                          </properties>
                                        </node>
                                        <node id="5026ddff-b9db-4e8e-a7a5-04ca5d41c90f" concept="Editor.Space" />
                                        <node id="1c1aed62-8a25-4caa-bb4b-3899a8f97b3f" concept="Editor.Property" name="url">
                                          <properties>
                                            <slot>url</slot>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="11b54b91-8df6-4cec-8373-ddf330b5abb7" concept="Editor.Indent">
                          <children role="cells">
                                        <node id="15ad4641-f71c-47a5-969f-c8397e7b410e" concept="Editor.Children" name="headers">
                                          <properties>
                                            <slot>headers</slot>
                                            <emptyText>+ Header</emptyText>
                                            <spacing>1</spacing>
                                            <stacked>true</stacked>
                                            <gaps>None</gaps>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="993b834d-8fe3-4d39-a056-b44e0ba20674" concept="Editor.ConditionalBlock" name="('slot', 'method')">
                          <properties>
                            <slot>method</slot>
                            <value>POST</value>
                          </properties>
                          <children role="cells">
                                        <node id="6f007e3a-6dc4-49d8-b811-11ef16639694" concept="Editor.Line">
                                          <children role="cells">
                                                            <node id="9afc85a9-73ac-4ac8-84a9-01938807ab74" concept="Editor.Keyword" name="Body JSON:">
                                                              <properties>
                                                                <text>Body JSON:</text>
                                                              </properties>
                                                            </node>
                                                            <node id="529dc4b7-96c8-41d3-b381-78b829b3e809" concept="Editor.Space" />
                                                            <node id="d95f8be9-59b3-402d-aa3c-1f5276d4c341" concept="Editor.ChildInline" name="body">
                                                              <properties>
                                                                <slot>body</slot>
                                                                <emptyText>{ ... }</emptyText>
                                                              </properties>
                                                            </node>
                                          </children>
                                        </node>
                          </children>
                        </node>
                        <node id="1f1155c9-2b69-491e-a6d7-9fbe7feabb38" concept="Editor.ConditionalBlock" name="('slot', 'method')">
                          <properties>
                            <slot>method</slot>
                            <value>PUT</value>
                          </properties>
                          <children role="cells">
                                        <node id="45f00efb-f746-4347-b186-06648b21a52b" concept="Editor.Line">
                                          <children role="cells">
                                                            <node id="78f97605-5b2e-43fd-9786-71942dd1b658" concept="Editor.Keyword" name="Body JSON:">
                                                              <properties>
                                                                <text>Body JSON:</text>
                                                              </properties>
                                                            </node>
                                                            <node id="ea6e3079-d797-42d4-9118-0388a5731392" concept="Editor.Space" />
                                                            <node id="7a630520-23e6-4a3f-a769-9a0d577a741c" concept="Editor.ChildInline" name="body">
                                                              <properties>
                                                                <slot>body</slot>
                                                                <emptyText>{ ... }</emptyText>
                                                              </properties>
                                                            </node>
                                          </children>
                                        </node>
                          </children>
                        </node>
                        <node id="6e40d370-a2ed-4245-9469-8e58358f8fb0" concept="Editor.ConditionalBlock" name="('slot', 'method')">
                          <properties>
                            <slot>method</slot>
                            <value>PATCH</value>
                          </properties>
                          <children role="cells">
                                        <node id="e5ec57bd-5ca7-4d2a-9c95-9bea779c5b05" concept="Editor.Line">
                                          <children role="cells">
                                                            <node id="aa6ca9fb-1d32-4f96-b946-04c6cb89ba83" concept="Editor.Keyword" name="Body JSON:">
                                                              <properties>
                                                                <text>Body JSON:</text>
                                                              </properties>
                                                            </node>
                                                            <node id="05530467-f8a2-499c-8b54-057bfe436b21" concept="Editor.Space" />
                                                            <node id="5a1f826b-fdb7-4730-8ef8-32a73716acad" concept="Editor.ChildInline" name="body">
                                                              <properties>
                                                                <slot>body</slot>
                                                                <emptyText>{ ... }</emptyText>
                                                              </properties>
                                                            </node>
                                          </children>
                                        </node>
                          </children>
                        </node>
                        <node id="275740f3-b1f5-488e-afa7-b5e94d899118" concept="Editor.Indent">
                          <children role="cells">
                                        <node id="3f724516-1d9b-45ec-acc6-6c18ef0c1f0b" concept="Editor.Children" name="assertions">
                                          <properties>
                                            <slot>assertions</slot>
                                            <emptyText>+ Assertion</emptyText>
                                            <spacing>1</spacing>
                                            <stacked>true</stacked>
                                            <gaps>None</gaps>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="d1b8eaf2-2a5b-4524-b64c-46f77fdf8db6" concept="Editor.Indent">
                          <children role="cells">
                                        <node id="dd562fec-5d73-4ba1-86b6-f7a00ed74b21" concept="Editor.Children" name="exports">
                                          <properties>
                                            <slot>exports</slot>
                                            <emptyText>+ Store</emptyText>
                                            <spacing>1</spacing>
                                            <stacked>true</stacked>
                                            <gaps>None</gaps>
                                          </properties>
                                        </node>
                          </children>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
