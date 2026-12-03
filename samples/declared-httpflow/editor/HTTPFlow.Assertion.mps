<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="a3f3396d-4372-4a5c-b7cb-db748a81691f" name="HTTPFlow.Assertion">
  <nodes>
    <node id="abcf2f58-19ce-4007-ba32-1e52e4abb9b3" concept="Editor.Notation">
      <properties>
        <conceptKey>HTTPFlow.Assertion</conceptKey>
        <variant>default</variant>
      </properties>
      <children role="root">
            <node id="b35a6d5e-ade8-45e9-80d0-e22c08197cbe" concept="Editor.Line">
              <children role="cells">
                        <node id="993cae6a-5b60-4cb0-8875-a9434fe556bf" concept="Editor.Conditional">
                          <properties>
                            <slot>type</slot>
                            <value>Status</value>
                          </properties>
                          <children role="cells">
                                        <node id="2df29ce0-cd50-4b31-ab32-ff1d208dff5d" concept="Editor.Keyword">
                                          <properties>
                                            <text>Status</text>
                                          </properties>
                                        </node>
                                        <node id="28bbd2cc-be9b-40f5-be13-5fa1dffbe1fa" concept="Editor.Space" />
                                        <node id="7dc8cec5-be39-4b8a-9afe-35f1043fd78d" concept="Editor.Punct">
                                          <properties>
                                            <text>==</text>
                                          </properties>
                                        </node>
                                        <node id="169f46ae-f5e0-4282-95e0-d346962b0ded" concept="Editor.Space" />
                                        <node id="0345fafd-896c-48b4-9d51-8dd1115fec9b" concept="Editor.Property">
                                          <properties>
                                            <slot>status</slot>
                                            <emptyText>&lt;status&gt;</emptyText>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="fc9289c3-0bf7-4724-842d-7b23724083cb" concept="Editor.Conditional">
                          <properties>
                            <slot>type</slot>
                            <value>Contains</value>
                          </properties>
                          <children role="cells">
                                        <node id="55e0aab1-93e5-4a0e-8f7b-885dbf234495" concept="Editor.Keyword">
                                          <properties>
                                            <text>Response contains</text>
                                          </properties>
                                        </node>
                                        <node id="41648881-7fa5-4563-8285-f68bb89528ca" concept="Editor.Space" />
                                        <node id="35f81241-9b92-41d1-8be4-c00d0f7213d6" concept="Editor.Property">
                                          <properties>
                                            <slot>value</slot>
                                            <emptyText>&lt;text&gt;</emptyText>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="3792e6fb-44e3-4968-b86d-0a302d867141" concept="Editor.Conditional">
                          <properties>
                            <slot>type</slot>
                            <value>Does not contain</value>
                          </properties>
                          <children role="cells">
                                        <node id="75c9c2eb-9070-4ad6-88ff-476b1603fd8c" concept="Editor.Keyword">
                                          <properties>
                                            <text>Response does not contain</text>
                                          </properties>
                                        </node>
                                        <node id="9ea12844-dcac-440d-85a6-6552960cd20d" concept="Editor.Space" />
                                        <node id="3e024d44-f856-43a9-93fb-86d41d3bb55c" concept="Editor.Property">
                                          <properties>
                                            <slot>value</slot>
                                            <emptyText>&lt;text&gt;</emptyText>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="860214d3-b1cf-4ad0-884e-482266c702d6" concept="Editor.Conditional">
                          <properties>
                            <slot>type</slot>
                            <value>Starts with</value>
                          </properties>
                          <children role="cells">
                                        <node id="31b3b171-9ffc-47b5-8960-dc0fa99343af" concept="Editor.Keyword">
                                          <properties>
                                            <text>Response starts with</text>
                                          </properties>
                                        </node>
                                        <node id="442107fa-dbb5-4b7c-90e8-45429d4386ee" concept="Editor.Space" />
                                        <node id="a7060051-162e-498b-a01b-afd7c93c151b" concept="Editor.Property">
                                          <properties>
                                            <slot>value</slot>
                                            <emptyText>&lt;text&gt;</emptyText>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="ff580aff-4428-42ea-bc70-ae571d2b3ba0" concept="Editor.Conditional">
                          <properties>
                            <slot>type</slot>
                            <value>Ends with</value>
                          </properties>
                          <children role="cells">
                                        <node id="5a0da8a5-53f3-4c7f-a177-aec9e75e7760" concept="Editor.Keyword">
                                          <properties>
                                            <text>Response ends with</text>
                                          </properties>
                                        </node>
                                        <node id="533202a3-d737-4066-b31b-a1a4ba6f2aa6" concept="Editor.Space" />
                                        <node id="dd583fd4-2302-42bf-96a6-6bfbef6e9cc5" concept="Editor.Property">
                                          <properties>
                                            <slot>value</slot>
                                            <emptyText>&lt;text&gt;</emptyText>
                                          </properties>
                                        </node>
                          </children>
                        </node>
                        <node id="00c49de9-37fd-4776-ad54-b2e44578fa68" concept="Editor.Conditional">
                          <properties>
                            <slot>type</slot>
                            <value>Equals</value>
                          </properties>
                          <children role="cells">
                                        <node id="feba7640-0c16-4b58-bacd-8201a7e53430" concept="Editor.Keyword">
                                          <properties>
                                            <text>Response equals</text>
                                          </properties>
                                        </node>
                                        <node id="ae7e34e4-0e55-410b-8f93-89b63862ed09" concept="Editor.Space" />
                                        <node id="f90aab7d-7507-43cf-9cd8-f9941fbdc437" concept="Editor.Property">
                                          <properties>
                                            <slot>value</slot>
                                            <emptyText>&lt;text&gt;</emptyText>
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
